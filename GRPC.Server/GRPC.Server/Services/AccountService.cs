using Google.Rpc;
using Grpc.Core;
using System.Text.Json;

namespace GRPC.Server.Services
{
    public class AccountService : AccountsService.AccountsServiceBase
    {
        public override Task<AccountsResponse> Create(AccountsRequest request, ServerCallContext context)
        {


            var status = new Google.Rpc.Status
            {
                Code = (int)Code.InvalidArgument,
                Message = "Erro de validação de dados"
            };

            // 2. Adiciona detalhes estruturados usando os tipos padrão do Google
            status.Details.Add(Google.Protobuf.WellKnownTypes.Any.Pack(new BadRequest
            {
                FieldViolations =
                {
                    new BadRequest.Types.FieldViolation
                    {
                        Field = "email",
                        Description = "E-mail já cadastrado na base de dados."
                    }
                }
            }));
            throw status.ToRpcException();
            return Task.FromResult<AccountsResponse>(new AccountsResponse { Id = Guid.NewGuid().ToString() });
        }
    }
}
