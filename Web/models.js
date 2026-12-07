export class Booking {
    constructor({
        id = null,
        roomId = '',
        title = '',
        organizer = '',
        attendees = 0,
        start = '',
        end = '',
    } = {}) {
        this.id = id;
        this.roomId = roomId;
        this.title = title;
        this.organizer = organizer;
        this.attendees = attendees;
        this.start = start;
        this.end = end;
    }
}

export class Room {
    constructor({
        roomId = 1,
        id = '',
        name = '',
        capacity = 0,
    } = {}) {
        this.roomId = roomId;
        this.id = id;
        this.name = name;
        this.capacity = capacity;
    }
}

