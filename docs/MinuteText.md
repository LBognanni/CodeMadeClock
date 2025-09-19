# MinuteText

A text shape that displays the current minute

Shares the same properties as the TextShape, however the `Text` property is ignored.


See [TextShape](TextShape.md)

## Properties
### Centered

`true` if the text should be centered at `Position`, false if it shoud begin at `Position`



### Color

Color of the text. It should be a simple color, gradients are not supported.



See [Colors](Colors.md)
### Font

Name of the font. It should be a font that is installed in the system
If `FontFile` is specified, this will be ignored.



### FontFile

Name of a custom font file that should be redistributed with this skin.
If using this, the `Font` property is ignored



### FontSize

Font size




---

## Example

```json
{	
    "$type": "MinuteText",
    "FontName": "Tahoma",
    "FontSize": 6,
    "Color": "#cefc",
    "Centered": true,
    "Position": {
        "X": 50,
        "Y": 67
    }
},

```
