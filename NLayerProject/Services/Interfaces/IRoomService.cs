using NLayerProject.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace NLayerProject.Services.Interfaces
{
    public interface IRoomService
    {
        Task Add(Room room);
        Task Delete(int id);
        Task Update(Room room);
        Task<List<Room>> SelectAllRooms();
        Task CheckIn(int roomId);
        Task CheckOut(int roomId);
    }
}
