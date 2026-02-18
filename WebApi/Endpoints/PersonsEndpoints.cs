using Aplication.DTOs.Persons;
using Aplication.UseCases.Persons;

namespace WebApi.Endpoints
{
    public static class PersonsEndpoints
    {
        public static void MapPersonsEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/persons").WithTags("Persons");

            // GET / - GetAllPersons (debe estar antes de GET /{id})
            group.MapGet("/", async (GetAllPersonsUseCase useCase) =>
            {
                try
                {
                    var persons = await useCase.ExecuteAsync();
                    return Results.Ok(persons);
                }
                catch (Exception ex)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
            }).WithName("GetAllPersons")
             .WithSummary("Obtener todas las personas")
             .Produces(StatusCodes.Status200OK)
             .Produces(StatusCodes.Status500InternalServerError);

            // GET /{id}
            group.MapGet("/{id:guid}", async (GetPersonByIdUseCase useCase, Guid id) =>
            {
                try
                {
                    var result = await useCase.ExecuteAsync(id);
                    return Results.Ok(result);
                }
                catch(InvalidOperationException ex)
                {
                    return Results.NotFound(new { error = ex.Message });
                }
               
            }).WithName("GetPersonById")
            .WithSummary("Obtener una persona por su Id")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

            // GET /code/{code}
            group.MapGet("/code/{code}", async (GetPersonByCodeUseCase useCase, string code) =>
            {
                try
                {
                    var person = await useCase.ExecuteAsync(code);
                    return Results.Ok(person);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.NotFound(new { error = ex.Message });
                }
                catch (Exception ex)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
            }).WithName("GetPersonByCode")
             .WithSummary("Buscar personas por código")
             .Produces(StatusCodes.Status200OK)
             .Produces(StatusCodes.Status404NotFound)
             .Produces(StatusCodes.Status500InternalServerError);

            // POST /
            group.MapPost("/", async (CreatePersonUseCase useCase, CreatePersonDto dto) =>
            {
                try
                {
                    var person = await useCase.ExecuteAsync(dto);
                    return Results.Created($"/api/persons/{person.Id}", person);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
                catch(Exception ex)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
            }).WithName("CreatePerson")
            .WithSummary("Crear una nueva persona")
            .Produces(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError);

            // PUT /{id}
            group.MapPut("/{id:guid}", async (UpdatePersonUseCase useCase, Guid id, UpdatePersonDto dto) =>
            {
                if (id != dto.Id)
                {
                    return Results.BadRequest(new { error = "El Id en la URL no coincide con el Id en el cuerpo de la solicitud." });
                }

                try
                {
                    var person = await useCase.ExecuteAsync(dto);
                    return Results.Ok(person);

                }
                catch(InvalidOperationException ex)
                {
                    return Results.NotFound(new { error = ex.Message });
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
                catch (Exception ex)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
            }).WithName("UpdatePerson")
            .WithSummary("Actualizar una persona existente")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError);

            // DELETE /{id}
            group.MapDelete("/{id:guid}", async (DeletePersonUseCase useCase, Guid id) =>
            {
                try
                {
                    await useCase.ExecuteAsync(id);
                    return Results.NoContent();
                }
                catch(InvalidOperationException ex)
                {
                    return Results.NotFound(new { error = ex.Message });
                }
                catch(Exception ex)
                {
                    return Results.StatusCode(StatusCodes.Status500InternalServerError);
                }
            }).WithName("DeletePerson")
            .WithSummary("Eliminar una persona existente")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError);
        }

    }
}
