using NLayerProject.Entities;
using NLayerProject.Repositories.Repositories;
using NLayerProject.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace NLayerProject.Services.Service
{
    public class RoomService : IRoomService
    {
        private readonly IRoomREPO _repo;

        public RoomService(IRoomREPO repo)
        {
            _repo = repo;
        }

        public async Task Add(Room room)
        {
            await _repo.Add(room);
        }

        public async Task Delete(int id)
        {
            await _repo.Delete(id);
        }

        public async Task Update(Room room)
        {
            await _repo.Update(room);
        }

        public async Task<List<Room>> SelectAllRooms()
        {
            return await _repo.SelectAllRooms();
        }
        
        public async Task CheckIn(int roomId)
        {
            await _repo.CheckIn(roomId);
        }

        public async Task CheckOut(int roomId)
        {
            await _repo.CheckOut(roomId);
        }
    }
}
