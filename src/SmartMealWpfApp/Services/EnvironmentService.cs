using System;
using System.Collections.Generic;

namespace SmartMealWpfApp.Services;

public class EnvironmentService
{
    public List<Models.EnvironmentVariable> LoadVariables(IEnumerable<string> variableNames)
    {
        var variables = new List<Models.EnvironmentVariable>();

        foreach (var name in variableNames)
        {
            var envValue = Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.User)
                ?? Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.Machine)
                ?? string.Empty;

            variables.Add(new Models.EnvironmentVariable
            {
                Name = name,
                Value = envValue,
                DefaultValue = envValue // можно задать дефолтные значения здесь
            });
        }

        return variables;
    }

    public void SaveVariables(IEnumerable<Models.EnvironmentVariable> variables)
    {
        foreach (var variable in variables)
        {
            Environment.SetEnvironmentVariable(
                variable.Name,
                string.IsNullOrEmpty(variable.Value) ? null : variable.Value,
                EnvironmentVariableTarget.User);
        }
    }
}
