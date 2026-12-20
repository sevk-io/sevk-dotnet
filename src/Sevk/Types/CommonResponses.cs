namespace Sevk.Types;

public class BatchItemError
{
    public string Code { get; set; } = "";
    public string Message { get; set; } = "";
    public Dictionary<string, List<string>>? Fields { get; set; }
}

public class SendBatchResult
{
    public string? Id { get; set; }
    public BatchItemError? Error { get; set; }
}

public class SendBatchResponse
{
    public List<SendBatchResult> Results { get; set; } = new();
    public int SuccessCount { get; set; }
    public int FailedCount { get; set; }
}

public class DeleteResponse
{
    public string Id { get; set; } = "";
    public bool Deleted { get; set; }
}
