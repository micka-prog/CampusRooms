using CampusRooms.Data;
using CampusRooms.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusRooms.Controllers
{
    [ApiController]
    [Route("api/rooms")]
    public class RoomsApiController : ControllerBase
    {
        private readonly AppDbContext _db;

        public RoomsApiController(AppDbContext db)
        {
            _db = db;
        }

        private static RoomDto ToDto(Room room)
        {
            return new RoomDto
            {
                Id = room.Id,
                Code = room.Code,
                Name = room.Name,
                Seats = room.Seats,
                HasProjector = room.HasProjector,
                BuildingId = room.BuildingId ?? 0,
                BuildingName = room.Building?.Name ?? ""
            };
        }

        // GET /api/rooms: every room, sorted by code
        [HttpGet]
        public ActionResult<List<RoomDto>> GetAll()
        {
            List<RoomDto> rooms = _db.Rooms
                .Include(r => r.Building)
                .OrderBy(r => r.Code)
                .Select(r => new RoomDto
                {
                    Id = r.Id,
                    Code = r.Code,
                    Name = r.Name,
                    Seats = r.Seats,
                    HasProjector = r.HasProjector,
                    BuildingId = r.BuildingId ?? 0,
                    BuildingName = r.Building != null ? r.Building.Name : ""
                })
                .ToList();

            return Ok(rooms);
        }

        // GET /api/rooms/2: one room, or 404
        [HttpGet("{id:int}")]
        public ActionResult<RoomDto> GetOne(int id)
        {
            Room? room = _db.Rooms
                .Include(r => r.Building)
                .FirstOrDefault(r => r.Id == id);

            if (room == null)
            {
                return NotFound();
            }

            return Ok(ToDto(room));
        }

        // POST /api/rooms: create a room (201 Created, 400 Bad Request, 409 Conflict)
        [AllowAnonymous]
        [HttpPost]
        public ActionResult<RoomDto> Create(RoomInput input)
        {
            Building? building = _db.Buildings.Find(input.BuildingId);
            if (building == null)
            {
                ModelState.AddModelError("BuildingId", "That building does not exist");
                return ValidationProblem(ModelState);
            }

            Room room = new Room
            {
                Code = input.Code,
                Name = input.Name,
                Seats = input.Seats,
                HasProjector = input.HasProjector,
                BuildingId = input.BuildingId,
                Building = building
            };

            _db.Rooms.Add(room);
            try
            {
                _db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = "Another room already has that code" });
            }

            return CreatedAtAction(nameof(GetOne), new { id = room.Id }, ToDto(room));
        }

        // PUT /api/rooms/2: update all fields of one room (204 No Content, 400, 404, 409)
        [AllowAnonymous]
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, RoomInput input)
        {
            Room? room = _db.Rooms.Find(id);
            if (room == null)
            {
                return NotFound();
            }

            Building? building = _db.Buildings.Find(input.BuildingId);
            if (building == null)
            {
                ModelState.AddModelError("BuildingId", "That building does not exist");
                return ValidationProblem(ModelState);
            }

            room.Code = input.Code;
            room.Name = input.Name;
            room.Seats = input.Seats;
            room.HasProjector = input.HasProjector;
            room.BuildingId = input.BuildingId;

            try
            {
                _db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = "Another room already has that code" });
            }

            return NoContent();
        }

        // DELETE /api/rooms/2: remove one room (204 No Content, or 404)
        [AllowAnonymous]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            Room? room = _db.Rooms.Find(id);
            if (room == null)
            {
                return NotFound();
            }

            _db.Rooms.Remove(room);
            _db.SaveChanges();
            return NoContent();
        }
    }
}