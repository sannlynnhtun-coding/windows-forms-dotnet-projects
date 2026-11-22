namespace BusinessPracticeSystem.Features.Home.CollectionHome;

public sealed record ShowCollectionHomeRequest;
public sealed record BusinessTitleChoice(int Id, string Title);
public sealed record ShowCollectionHomeResponse(IReadOnlyList<BusinessTitleChoice> Titles);
