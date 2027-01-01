using Xunit;

// OrmLite keeps its dialect, converters and interceptors in static fields, so only one engine can be active at a time.
[assembly: CollectionBehavior(DisableTestParallelization = true)]