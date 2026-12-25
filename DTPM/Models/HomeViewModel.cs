namespace DTPM.Models;

public sealed class HomeViewModel
{
    public IReadOnlyList<Sp> FeaturedProducts { get; init; } = [];
    public IReadOnlyList<VwPccauHinh> FeaturedBuilds { get; init; } = [];
    public IReadOnlyList<Loaisp> Categories { get; init; } = [];
    public bool IsUsingDemoData { get; init; }
}
