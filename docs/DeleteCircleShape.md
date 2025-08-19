# DeleteCircleShape

Represents a circle that deletes/clears the circular area on the canvas. Inherits from CircleShape.



## Properties
### Position

Represents the center of the circle



See [Vertex](Vertex.md)
### Radius

Circle radius



### Color

Circle color. Inherited from CircleShape but not used in rendering since this shape clears the area.



See [Colors](Colors.md)

---

## Example

```json
{
    "$type": "DeleteCircleShape",
    "Position": {
        "X": 49,
        "Y": 49
    },
    "Radius": 43
}

```

## Behavior

The DeleteCircleShape clears the circular area to transparent, effectively "erasing" any content within the specified radius from the center position. This is useful for creating cutout effects or removing portions of previously drawn content.

