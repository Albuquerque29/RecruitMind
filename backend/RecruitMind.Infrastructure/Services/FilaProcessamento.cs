using System.Threading.Channels;
using RecruitMind.Application.Interfaces;

namespace RecruitMind.Infrastructure.Services;

public class FilaProcessamento : IFilaProcessamento
{
    private readonly Channel<Guid> _canal = Channel.CreateUnbounded<Guid>();

    public ValueTask EnfileirarAsync(Guid candidaturaId)
    {
        return _canal.Writer.WriteAsync(candidaturaId);
    }

    public ValueTask<Guid> DesenfileirarAsync(CancellationToken cancellationToken)
    {
        return _canal.Reader.ReadAsync(cancellationToken);
    }
}
