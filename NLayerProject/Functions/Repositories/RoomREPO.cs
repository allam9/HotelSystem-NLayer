using Dapper;
using NLayerProject.Entities;
using NLayerProject.Repositories.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NLayerProject.Functions.Repositories
{
    public class RoomREPO : IRoomREPO
    {
        public async Task Add(Room room)
        {
            using IDbConnection db = ConnectionString.GetConnection();

            await db.ExecuteAsync(
                "AddRoom",
                room,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task Delete(int id)
        {
            using IDbConnection db = ConnectionString.GetConnection();

            await db.ExecuteAsync(
                "DeleteRoom",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<List<Room>> SelectAllRooms()
        {
            using IDbConnection db = ConnectionString.GetConnection();

            var result = db.Query<Room>(
                "SelectAllRooms",
                commandType: CommandType.StoredProcedure
            );
            return result.AsList();
        }

        public async Task Update(Room room)
        {
            using IDbConnection db = ConnectionString.GetConnection();

            await db.ExecuteAsync(
                "UpdateRoom",
                room,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task CheckIn(int roomId)
        {
            using IDbConnection db = ConnectionString.GetConnection();
            await db.ExecuteAsync(
                "CheckInRoom",
                new { Id = roomId },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task CheckOut(int roomId)
        {
            using IDbConnection db = ConnectionString.GetConnection();
            await db.ExecuteAsync(
                "CheckOutRoom",
                new { Id = roomId },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
