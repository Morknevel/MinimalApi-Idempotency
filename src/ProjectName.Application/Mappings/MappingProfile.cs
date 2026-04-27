using AutoMapper;
using ProjectName.Application.Features.Todo.Commands.CreateTodo;
using ProjectName.Application.Features.Todo.Queries.GetTodo;
using ProjectName.Application.Features.Todo.Queries.GetTodoList;
using ProjectName.Domain.Models;

namespace ProjectName.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Todo, GetTodoListDto>()
            .ForMember(
                dest => dest.Status,
                opt => opt.MapFrom
                (
                    src => ((TodoStatus?)src.Status).ToString()
                )
            );

        CreateMap<Todo, TodoResponse>()
            .ForMember(
                dest => dest.Status,
                opt => opt.MapFrom
                (
                    src => ((TodoStatus?)src.Status).ToString()
                )
            );

        CreateMap<CreateTodoCommand, Todo>()
            .ForMember(
                dest => dest.Id,
                opt => opt.MapFrom(
                    src => Guid.NewGuid()
                )
            );
    }
}
