using API.Controllers;
using API.Data;
using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NuGet.Packaging.Signing;

namespace API.Controllers.Tests
{
    [TestClass]
    public class ControllerTests
    {
        private APIContext _context = null!;
        private Controller _controller = null!;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<APIContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new TestApiContext(options);
            _context.Room.Add(new Room
            {
                Id = "atelier",
                Name = "L'Atelier",
                Capacity = 8
            });
            _context.SaveChanges();

            _controller = new Controller(_context);
        }

        [TestCleanup]
        public void Cleanup() => _context.Dispose();

        [TestMethod]
        public async Task Rooms_ReturnsAllRooms()
        {
            var result = await _controller.Rooms();

            Assert.AreEqual(1, result.Value!.Count);
            Assert.AreEqual("atelier", result.Value[0].Id);
        }

        [TestMethod]
        public async Task Bookings_FiltersByRoomAndDate_AndSortsByStart()
        {
            _context.Booking.AddRange(
                NewBooking(start: "2031-03-12T11:00", end: "2031-03-12T12:00"),
                NewBooking(start: "2031-03-12T09:00", end: "2031-03-12T10:00"),
                NewBooking(roomId: "atelier", start: "2031-03-13T09:00", end: "2031-03-13T10:00"));
            await _context.SaveChangesAsync();

            var result = await _controller.Bookings("atelier", "2031-03-12");

            Assert.AreEqual(2, result.Value!.Count);
            Assert.IsTrue(result.Value[0].Start < result.Value[1].Start);
            Assert.IsTrue(result.Value.All(b => b.Start.Date == new DateTime(2031, 3, 12)));
        }

        [TestMethod]
        public async Task CreateBookings_ValidBooking_CreatesBooking()
        {
            var booking = NewBooking();

            var result = await _controller.CreateBookings(booking);
            var created = result.Result as CreatedAtActionResult;

            Assert.AreSame(booking, created.Value);
            Assert.AreEqual(1, await _context.Booking.CountAsync());
        }

        [TestMethod]
        public async Task CreateBookings_UnknownRoom_Returns404()
        {
            var result = await _controller.CreateBookings(NewBooking(roomId: "unknown"));

            Assert.IsInstanceOfType(result.Result, typeof(ObjectResult));
            Assert.AreEqual(404, ((ObjectResult)result.Result!).StatusCode);
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(9)]
        public async Task CreateBookings_AttendeesOutsideCapacity_Returns400(int attendees)
        {
            var booking = NewBooking();
            booking.Attendees = attendees;

            var result = await _controller.CreateBookings(booking);

            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
        }

        [DataTestMethod]
        [DataRow("2031-03-12T07:59", "2031-03-12T09:00")]
        [DataRow("2031-03-12T17:00", "2031-03-12T18:01")]
        public async Task CreateBookings_OutsideBusinessHours_Returns400(string start, string end)
        {
            var result = await _controller.CreateBookings(NewBooking(start: start, end: end));

            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
        }

        [TestMethod]
        public async Task CreateBookings_CrossesDay_Returns400()
        {
            var result = await _controller.CreateBookings(
                NewBooking(start: "2031-03-12T17:00", end: "2031-03-13T09:00"));

            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
        }

        [DataTestMethod]
        [DataRow("2031-03-12T10:00", "2031-03-12T10:00")]
        [DataRow("2031-03-12T11:00", "2031-03-12T10:00")]
        public async Task CreateBookings_EndNotAfterStart_Returns400(string start, string end)
        {
            var result = await _controller.CreateBookings(NewBooking(start: start, end: end));

            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
        }

        [TestMethod]
        public async Task CreateBookings_OverlappingBooking_Returns409()
        {
            _context.Booking.Add(NewBooking(start: "2031-03-12T09:00", end: "2031-03-12T10:00"));
            await _context.SaveChangesAsync();

            var result = await _controller.CreateBookings(
                NewBooking(start: "2031-03-12T09:30", end: "2031-03-12T10:30"));

            Assert.IsInstanceOfType(result.Result, typeof(ObjectResult));
            Assert.AreEqual(409, ((ObjectResult)result.Result!).StatusCode);
        }

        [TestMethod]
        public async Task CreateBookings_ContainingExistingBooking_Returns409()
        {
            _context.Booking.Add(NewBooking(start: "2031-03-12T09:30", end: "2031-03-12T10:00"));
            await _context.SaveChangesAsync();

            var result = await _controller.CreateBookings(
                NewBooking(start: "2031-03-12T09:00", end: "2031-03-12T11:00"));

            Assert.IsInstanceOfType(result.Result, typeof(ObjectResult));
            Assert.AreEqual(409, ((ObjectResult)result.Result!).StatusCode);
        }

        [TestMethod]
        public async Task CreateBookings_AdjacentBookings_DoNotConflict()
        {
            _context.Booking.Add(NewBooking(start: "2031-03-12T09:00", end: "2031-03-12T10:00"));
            await _context.SaveChangesAsync();

            var result = await _controller.CreateBookings(
                NewBooking(start: "2031-03-12T10:00", end: "2031-03-12T11:00"));

            var created = result.Result as CreatedAtActionResult;

            Assert.IsNotNull(created.Value);
        }

        [TestMethod]
        public async Task DeleteBooking_RemovesBookingAndFreesTimeSlot()
        {
            var existing = NewBooking(start: "2031-03-12T09:00", end: "2031-03-12T10:00");
            _context.Booking.Add(existing);
            await _context.SaveChangesAsync();

            var deleteResult = await _controller.DeleteBooking(existing.Id);

            Assert.IsInstanceOfType(deleteResult, typeof(OkResult));
            Assert.AreEqual(0, await _context.Booking.CountAsync());

            var createResult = await _controller.CreateBookings(
                NewBooking(start: "2031-03-12T09:00", end: "2031-03-12T10:00"));


            var created = createResult.Result as CreatedAtActionResult;

            Assert.IsNotNull(created.Value);
        }

        private static Booking NewBooking(
            string roomId = "atelier",
            string start = "2031-03-12T09:00",
            string end = "2031-03-12T10:00")
        {
            return new Booking
            {
                RoomId = roomId,
                Title = "Sprint retro",
                Organizer = "Camille",
                Attendees = 5,
                Start = DateTime.Parse(start),
                End = DateTime.Parse(end)
            };
        }
    }
}