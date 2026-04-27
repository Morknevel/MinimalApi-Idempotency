using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectName.SharedKernel;

namespace ProjectName.Domain.Todos;
public sealed record TodoCreatedDomainEvent(Guid TodoItemId) : IDomainEvent;
