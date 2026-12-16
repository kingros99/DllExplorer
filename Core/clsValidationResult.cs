using System;
using System.Collections.Generic;
using System.Text;

namespace DllExplorer.Core;

public class clsValidationResult
{
    #region Fields

    public List<string> Errors = new List<string>();

    #endregion

    #region Properties

    public bool IsValid => Errors.Count == 0;

    #endregion

    #region Methods

    public void AddError(string error)
    {
        if (String.IsNullOrWhiteSpace(error)) { return; }

        Errors.Add(error);
    }
    public void AddErrors(List<string> errors)
    {
        Errors.AddRange(errors);
    }

    #endregion
}
