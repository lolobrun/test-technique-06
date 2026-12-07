import { Booking, Room } from './models.js';

const API_BASE_URL = window.API_BASE_URL || 'http://localhost:3000';
const roomSelect = document.querySelector('#room');
const dateInput = document.querySelector('#date');
const bookingList = document.querySelector('#bookings');
const bookingCount = document.querySelector('#booking-count');
const bookingForm = document.querySelector('#booking-form');
const submitButton = document.querySelector('#submit-booking');
const attendeesInput = document.querySelector('#attendees');
const capacityHint = document.querySelector('#capacity-hint');
const notice = document.querySelector('#notice');

let rooms = [];
let currentBookings = [];
let bookingRequestId = 0;

function localDateString(date) {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

function getErrorMessage(status, responseBody) {
  if (responseBody && typeof responseBody === 'object') {
    const apiMessage = responseBody.error?.message || responseBody.message;
    if (apiMessage) return apiMessage;
  }

  if (typeof responseBody === 'string' && responseBody.trim()) {
    try {
      const parsed = JSON.parse(responseBody);
      const apiMessage = parsed.error?.message || parsed.message;
      if (apiMessage) return apiMessage;
    } catch {
      return responseBody;
    }
  }

  if (status === 400) return 'Les informations saisies sont invalides. Vérifiez les champs et les horaires.';
  if (status === 404) return 'La salle ou la réservation demandée est introuvable.';
  if (status === 409) return 'Ce créneau est déjà réservé.';
  return `Une erreur est survenue (HTTP ${status}).`;
}

async function apiRequest(path, options = {}) {
  let response;
  try {
    response = await fetch(`${API_BASE_URL}${path}`, {
      ...options,
      headers: {
        ...(options.body ? { 'Content-Type': 'application/json' } : {}),
        ...options.headers,
      },
    });
  } catch {
    throw new Error(`Impossible de joindre l’API (${API_BASE_URL}). Vérifiez qu’elle est démarrée.`);
  }

  if (!response.ok) {
    const responseBody = await response.text();
    throw new Error(getErrorMessage(response.status, responseBody));
  }

  if (response.status === 204) return null;
  const content = await response.text();
  return content ? JSON.parse(content) : null;
}

function showNotice(message, type) {
  notice.textContent = message;
  notice.className = `notice notice-${type}`;
  notice.hidden = false;
}

function clearNotice() {
  notice.hidden = true;
  notice.textContent = '';
}

function formatTime(value) {
  return String(value).slice(11, 16);
}

function updateCapacity() {
  const room = rooms.find((item) => item.id === roomSelect.value);
  if (!room) {
    attendeesInput.removeAttribute('max');
    capacityHint.textContent = '';
    submitButton.disabled = true;
    return;
  }

  attendeesInput.max = String(room.capacity);
  capacityHint.textContent = `Capacité maximale : ${room.capacity} personnes.`;
  submitButton.disabled = false;
}

function renderBookings() {
  bookingList.replaceChildren();
  bookingCount.textContent = `${currentBookings.length} réservation${currentBookings.length > 1 ? 's' : ''}`;

  if (currentBookings.length === 0) {
    const empty = document.createElement('p');
    empty.className = 'empty-state';
    empty.textContent = 'Aucune réservation pour cette salle à cette date.';
    bookingList.append(empty);
    return;
  }

  for (const booking of currentBookings) {
    const item = document.createElement('article');
    item.className = 'booking-card';

    const time = document.createElement('p');
    time.className = 'booking-time';
    time.textContent = `${formatTime(booking.start)} – ${formatTime(booking.end)}`;

    const details = document.createElement('div');
    details.className = 'booking-details';

    const title = document.createElement('h3');
    title.textContent = booking.title;

    const organizer = document.createElement('p');
    organizer.textContent = `Organisé par ${booking.organizer}`;

    details.append(title, organizer);

    const cancelButton = document.createElement('button');
    cancelButton.className = 'button button-secondary';
    cancelButton.type = 'button';
    cancelButton.textContent = 'Annuler';
    cancelButton.setAttribute('aria-label', `Annuler la réservation « ${booking.title} »`);
    cancelButton.addEventListener('click', () => cancelBooking(booking));

    item.append(time, details, cancelButton);
    bookingList.append(item);
  }
}

async function loadBookings() {
  const requestId = ++bookingRequestId;
  const roomId = roomSelect.value;
  const date = dateInput.value;

  if (!roomId || !date) {
    currentBookings = [];
    renderBookings();
    return;
  }

  bookingList.innerHTML = '<p class="empty-state">Chargement des réservations…</p>';
  bookingCount.textContent = '';

  try {
    const params = new URLSearchParams({ roomId, date });
    const data = await apiRequest(`/Bookings?${params.toString()}`);
    if (requestId !== bookingRequestId) return;
    currentBookings = (data || []).map((booking) => new Booking(booking));
    renderBookings();
  } catch (error) {
    if (requestId !== bookingRequestId) return;
    currentBookings = [];
    bookingCount.textContent = '';
    bookingList.innerHTML = '<p class="empty-state">Impossible de charger les réservations.</p>';
    showNotice(error.message, 'error');
  }
}

async function cancelBooking(booking) {
  const cancelButtons = bookingList.querySelectorAll('button');
  cancelButtons.forEach((button) => { button.disabled = true; });

  try {
    await apiRequest(`/bookings/${encodeURIComponent(booking.id)}`, { method: 'DELETE' });
    showNotice('La réservation a bien été annulée.', 'success');
    await loadBookings();
  } catch (error) {
    showNotice(error.message, 'error');
    cancelButtons.forEach((button) => { button.disabled = false; });
  }
}

async function loadRooms() {
  try {
    const data = await apiRequest('/Rooms');
    rooms = (data || []).map((room) => new Room(room));
    roomSelect.replaceChildren();

    if (rooms.length === 0) {
      roomSelect.add(new Option('Aucune salle disponible', ''));
      roomSelect.disabled = true;
      updateCapacity();
      currentBookings = [];
      renderBookings();
      showNotice('Aucune salle n’est configurée dans l’API.', 'error');
      return;
    }

    for (const room of rooms) {
      roomSelect.add(new Option(`${room.name} · ${room.capacity} places`, room.id));
    }
    roomSelect.disabled = false;
    updateCapacity();
    await loadBookings();
  } catch (error) {
    roomSelect.replaceChildren(new Option('Impossible de charger les salles', ''));
    roomSelect.disabled = true;
    submitButton.disabled = true;
    showNotice(error.message, 'error');
    bookingList.innerHTML = '<p class="empty-state">Les réservations ne sont pas disponibles.</p>';
  }
}

roomSelect.addEventListener('change', () => {
  clearNotice();
  updateCapacity();
  loadBookings();
});

dateInput.addEventListener('change', () => {
  clearNotice();
  loadBookings();
});

bookingForm.addEventListener('submit', async (event) => {
  event.preventDefault();
  clearNotice();

  const room = rooms.find((item) => item.id === roomSelect.value);
  const date = dateInput.value;
  const startTime = document.querySelector('#start').value;
  const endTime = document.querySelector('#end').value;

  if (!room || !date || !bookingForm.reportValidity()) return;

  if (startTime >= endTime) {
    showNotice('L’heure de fin doit être après l’heure de début.', 'error');
    return;
  }

  const booking = {
    roomId: room.id,
    title: document.querySelector('#title').value.trim(),
    organizer: document.querySelector('#organizer').value.trim(),
    attendees: Number(attendeesInput.value),
    start: `${date}T${startTime}`,
    end: `${date}T${endTime}`,
  };

  submitButton.disabled = true;
  submitButton.textContent = 'Envoi en cours…';
  try {
    await apiRequest('/bookings', {
      method: 'POST',
      body: JSON.stringify(booking),
    });
    showNotice('La réservation a bien été créée.', 'success');
    bookingForm.reset();
    updateCapacity();
    await loadBookings();
  } catch (error) {
    showNotice(error.message, 'error');
  } finally {
    submitButton.textContent = 'Confirmer la réservation';
    updateCapacity();
  }
});

dateInput.value = localDateString(new Date());
loadRooms();
