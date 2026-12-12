namespace AutoHandel.Application.Common.Lists;

/// <summary>"Give me a page of list TItem": one query type for every list in the application.</summary>
public sealed record GetListQuery<TItem>(ListCriteria Criteria);
