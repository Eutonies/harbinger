using Microsoft.AspNetCore.Components;

namespace Harbinger.UI.Components;

public partial class HarbingerColorPickerComponent
{
    private const string DefaultColor = "#ffffff";

    [Parameter]
    public required string ColorPickerId { get; set; }

    [Parameter]
    public required Action<string> OnColorChanged { get; set; }

    [Parameter]
    public string? InitialColor { get; set; }

    private string? _currentSelection;
    private string SelectedColor {
        get => _currentSelection ??= (InitialColor ?? DefaultColor); 
        set
        {
            if (value == _currentSelection)
                return;
            _currentSelection = value;
            OnColorChanged(_currentSelection);
        } 
    
    }

    private string? _jsInitString;
    private string JsInitString => _jsInitString ??= $@"
    var colorisId = '{ColorPickerId}'
    if(!{JsUI.GlobalInitObjectName}.has(colorisId)) {{
        Coloris({{
            theme: 'polaroid',
            themeMode: 'auto',
            formatToggle: true,
            alpha: true,
            forceAlpha: true,
            swatches: [
                'DarkSlateGray',
                '#2a9d8f',
                '#e9c46a',
                'coral',
                'rgb(231, 111, 81)',
                'Crimson',
                '#023e8a',
                '#0077b6',
                'hsl(194, 100%, 39%)',
                '#00b4d8',
                '#48cae4'
            ]
        }})
       {JsUI.GlobalInitObjectName}.add(colorisId)

";


}
