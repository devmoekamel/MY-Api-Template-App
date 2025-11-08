using Ping.EndPoints;

namespace Ping.Extention;
public static class RegisterEndPoints
{

    public static void AddEndPoints(this WebApplication app)
    {
        var endPointDefinitions = typeof(Program).Assembly.ExportedTypes
            .Where(t => t.IsSubclassOf(typeof(EndPointDefinition)) && !t.IsAbstract && !t.IsInterface)
            .Select(Activator.CreateInstance)
            .Cast<EndPointDefinition>()
            .ToList();
        foreach (var endPointDefinition in endPointDefinitions)
        {
            endPointDefinition.DefineEndpoints(app);
        }
    }
}

