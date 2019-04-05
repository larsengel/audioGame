using System.Collections.Generic;

public class ConditionsEvaluator
{
    public bool evaluateConditions(List<Variables> activeVariables, List<Variables> necessaryVariables)
    {
        var valid = true;
        foreach (var necessaryVariable in necessaryVariables) {
            if (!activeVariables.Contains(necessaryVariable)) {
                valid = false;
            }
        }

        return valid;
    }
}