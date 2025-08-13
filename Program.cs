
using BackendMachineCode.DBContext;
using BackendMachineCode.Interface;
using BackendMachineCode.Mapper;
using BackendMachineCode.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace BackendMachineCode
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy =>
                    {
                        policy.AllowAnyOrigin()
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });


            // Add services to the container.

            builder.Services.AddDbContext<UserContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("UserConnection")));

            //builder.Services.AddControllers();

            builder.Services.AddScoped<IUser, UserServices>();
            builder.Services.AddScoped<IState, StateServices>();
            builder.Services.AddScoped<ICity,CityService>();
            builder.Services.AddAutoMapper(typeof(UserMapper));

            builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });


            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseCors("AllowAll");
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
