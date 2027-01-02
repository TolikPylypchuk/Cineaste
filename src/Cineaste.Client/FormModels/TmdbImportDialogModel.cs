namespace Cineaste.Client.FormModels;

public class TmdbImportDialogModel(ListKindModel kind, Guid? parentFranchiseId)
{
    public const string TmdbIdInvalidError = "TmdbImport.TmdbId.Invalid";

    private int? tmdbId;
    private readonly Guid? parentFranchiseId = parentFranchiseId;

    public int? TmdbId
    {
        get => this.tmdbId;
        set
        {
            this.tmdbId = value;
            this.ValidationErrors = [];
            if (value is not null && value <= 0)
            {
                this.ValidationErrors = this.ValidationErrors.Add(TmdbIdInvalidError);
            }
        }
    }

    public ListKindModel Kind { get; set; } = kind;

    public ImmutableHashSet<string> ValidationErrors { get; private set; } = [];

    public bool IsValid =>
        this.ValidationErrors.Count == 0;

    public TmdbImportRequest? CreateRequest() =>
        this.IsValid && this.tmdbId is int id
            ? new(id, this.Kind.Id, this.parentFranchiseId)
            : null;
}
