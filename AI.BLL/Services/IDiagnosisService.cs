using AI.BLL.DTO;

namespace AI.BLL.Services;

public interface IDiagnosisService
{
    Task<DiagnoseResponse> DiagnoseAsync(DiagnoseRequest request, CancellationToken ct = default);
}
