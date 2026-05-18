// C# script for creating manual partitions in a semantic model table
// AH 15-May-2026

// Create monthly partitions in the format YYYYQQMM
var firstPartition = new DateTime(2023, 1, 1); // First partition date
var lastPartition  = new DateTime(2027, 12, 1); // Last partition date

// Explicit table reference
var table = Model.Tables["tableName"];

// Get M template
var templateM = table.GetAnnotation("PartitionTemplateM");
if (string.IsNullOrEmpty(templateM))
    throw new Exception("No M partition template!");

// Clear partitions (TE3 way)
foreach (var p in table.Partitions.ToList())
{
    p.Delete();
}

var currentPartition = firstPartition;

while (currentPartition <= lastPartition)
{
    var nextPartition = currentPartition.AddMonths(1);

    // Format M dates
    var rangeStart = $"#date({currentPartition.Year},{currentPartition.Month},{currentPartition.Day})";
    var rangeEnd   = $"#date({nextPartition.Year},{nextPartition.Month},{nextPartition.Day})";

    // Partition name
    //var partitionName = $"fact_tgtk_prices_{currentPartition:yyyyMM}";
    int quarter = ((currentPartition.Month - 1) / 3) + 1;
    var partitionName = $"{currentPartition.Year}Q{quarter}{currentPartition:MM}";


    // Inject into template
    //var partitionQuery = string.Format(templateM, rangeStart, rangeEnd);
    var partitionQuery = templateM
    .Replace("%%RangeStart%%", rangeStart)
    .Replace("%%RangeEnd%%", rangeEnd);

    // Create partition (TE3 syntax)
    //var partition = table.AddPartition(partitionName);
    //partition.SourceType = PartitionSourceType.M;
    var partition = table.AddMPartition(partitionName, partitionQuery);

    // IMPORTANT: Set source using Expression
    partition.Expression = partitionQuery;

    currentPartition = nextPartition;
}

// Save changes (not required for TE3)
//Model.SaveChanges();