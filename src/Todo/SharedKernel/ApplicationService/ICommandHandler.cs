using MediatR;

namespace Todo.SharedKernel.ApplicationService;

public interface ITransactionalCommandHandler<in TCommand> : IRequestHandler<TCommand, CommandResponse> where TCommand : TransactionalCommand;

public interface INonTransactionalCommandHandler<in TCommand> : IRequestHandler<TCommand, CommandResponse> where TCommand : NonTransactionalCommand;