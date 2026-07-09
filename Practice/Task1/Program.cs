using System;

class Program
{
    static void Main(string[] args)
    {
        // Hansavahini Bhople  IT SSGMCE Task 1 Jul7

        int normalProcessingCount, qualityCheckedRequiredCount, priorityShipmentCount, totalProcessedCount;

        normalProcessingCount = qualityCheckedRequiredCount = priorityShipmentCount = totalProcessedCount = 0;

        for (int id = 1001; id <= 1020; id++)
        {
            if (id % 4 == 0)
            {
                qualityCheckedRequiredCount++;
            }
            else if (id % 5 == 0)
            {
                priorityShipmentCount++;
            }
            else
            {
                normalProcessingCount++;
            }

            totalProcessedCount++;
        }

        Console.WriteLine($"Total packages processed: {totalProcessedCount}");
        Console.WriteLine($"Normal packages processed: {normalProcessingCount}");
        Console.WriteLine($"Quality check required packages: {qualityCheckedRequiredCount}");
        Console.WriteLine($"Priority shipment packages: {priorityShipmentCount}");
    }
}