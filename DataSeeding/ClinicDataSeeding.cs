using ClinicSystem_Part01.Context;
using ClinicSystem_Part01.Entites;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClinicSystem_Part01.DataSeeding
{
    public class ClinicDataSeeding
    {
        public static async Task SeedAsync(ClinicDbContext context, string folderPath, CancellationToken ct = default)
        {
            try
            {
                if (!await context.clinics.AnyAsync())
                {
                    var Clinics = LoadFromJson<Clinic>(folderPath, "clinics.json");
                    context.clinics.AddRange(Clinics);
                    
                    if (context.ChangeTracker.HasChanges())
                    {
                        await context.SaveChangesAsync(ct);
                        Console.WriteLine("Seeding Successed");
                    }
                }

            }catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static List<T> LoadFromJson<T>(string folderPath, string fileName)
        {
            var fullPath = Path.Combine(folderPath, fileName);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException();

            var option = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };

            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(fullPath) , option) ?? [];
        }
    }
}
