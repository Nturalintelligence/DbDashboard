using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace DbService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DbController : ControllerBase
    {
        private static SqlConnection? _connection;

        // 1 Подключение к БД
        [HttpPost("connect")]
        public IActionResult Connect([FromQuery] string connectionString)
        {
            try
            {
                _connection = new SqlConnection(connectionString);
                _connection.Open();

                return Ok("Connected to SQL Server");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // 2 Получить версию SQL
        [HttpGet("version")]
        public IActionResult GetVersion()
        {
            if (_connection == null || _connection.State != System.Data.ConnectionState.Open)
                return BadRequest("No active connection");

            using var command = new SqlCommand("SELECT @@VERSION", _connection);
            var version = command.ExecuteScalar()?.ToString();

            return Ok(version);
        }

        // 3 Закрыть соединение
        [HttpPost("disconnect")]
        public IActionResult Disconnect()
        {
            if (_connection != null)
            {
                _connection.Close();
                _connection.Dispose();
                _connection = null;
            }

            return Ok("Disconnected");
        }
    }
}