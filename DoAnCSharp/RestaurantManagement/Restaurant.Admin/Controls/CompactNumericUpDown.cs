using System.Globalization;

namespace Restaurant.Admin.Controls;

public sealed class CompactNumericUpDown : NumericUpDown
{
    protected override void UpdateEditText()
    {
        Text = Value.ToString("0.###", CultureInfo.CurrentCulture);
    }
}
