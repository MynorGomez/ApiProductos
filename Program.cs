using Microsoft.EntityFrameworkCore;
using ApiProductos.Data;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------
// 🔹 Conexión a SQL Server
// -------------------------------------------------------
var sqlConnection = builder.Configuration.GetConnectionString("SqlServerConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(sqlConnection));

//🔹 Conexión a MySQL
/*var mySqlConnection = builder.Configuration.GetConnectionString("MySqlConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(mySqlConnection, ServerVersion.AutoDetect(mySqlConnection)));
*/

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger solo en entorno de desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 🔸 Si no tienes HTTPS configurado, puedes comentar esta línea
app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();
app.Run();
