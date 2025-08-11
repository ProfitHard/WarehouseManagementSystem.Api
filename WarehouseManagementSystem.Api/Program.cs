using Microsoft.EntityFrameworkCore;
using AutoMapper;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Bll.Services;
using WarehouseManagementSystem.Dal.Models;
using WarehouseManagementSystem.Dal;
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IResourceRepository, ResourceRepository>();
builder.Services.AddScoped<IUnitOfMeasureRepository, UnitOfMeasureRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IBalanceRepository, BalanceRepository>();
builder.Services.AddScoped<IInboundDocumentRepository, InboundDocumentRepository>();
builder.Services.AddScoped<IInboundResourceRepository, InboundResourceRepository>();
builder.Services.AddScoped<IOutboundDocumentRepository, OutboundDocumentRepository>();
builder.Services.AddScoped<IOutboundResourceRepository, OutboundResourceRepository>();
builder.Services.AddScoped<IResourceService, ResourceService>();
builder.Services.AddScoped<IUnitOfMeasureService, UnitOfMeasureService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IBalanceService, BalanceService>();
builder.Services.AddScoped<IInboundDocumentService, InboundDocumentService>();
builder.Services.AddScoped<IInboundResourceService, InboundResourceService>();
builder.Services.AddScoped<IOutboundDocumentService, OutboundDocumentService>();
builder.Services.AddScoped<IOutboundResourceService, OutboundResourceService>();

var mapperConfig = new MapperConfiguration(mc =>
{
    mc.CreateMap<Resource, ResourceDto>(); // Map from DAL Entity to BLL/API DTO
    mc.CreateMap<ResourceDto, Resource>(); // Map from BLL/API DTO to DAL Entity
    // Add other mappings here for other entities/DTOs
    mc.CreateMap<UnitOfMeasure, UnitOfMeasureDto>();
    mc.CreateMap<UnitOfMeasureDto, UnitOfMeasure>();
    mc.CreateMap<Customer, CustomerDto>();
    mc.CreateMap<CustomerDto, Customer>();
    // Balance
    mc.CreateMap<Balance, BalanceDto>();
    mc.CreateMap<BalanceDto, Balance>();
    //InboundDocument
    mc.CreateMap<InboundDocument, InboundDocumentDto>();
    mc.CreateMap<InboundDocumentDto, InboundDocument>();
    //InboundResource
    mc.CreateMap<InboundResource, InboundResourceDto>();
    mc.CreateMap<InboundResourceDto, InboundResource>();
    //OutboundDocument
    mc.CreateMap<OutboundDocument, OutboundDocumentDto>();
    mc.CreateMap<OutboundDocumentDto, OutboundDocument>();
    //OutboundResource
    mc.CreateMap<OutboundResource, OutboundResourceDto>();
    mc.CreateMap<OutboundResourceDto, OutboundResource>();
});
IMapper mapper = mapperConfig.CreateMapper();
builder.Services.AddSingleton(mapper);

// Configure DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Apply migrations
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate(); // Apply any pending migrations
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
    }
}

app.Run();