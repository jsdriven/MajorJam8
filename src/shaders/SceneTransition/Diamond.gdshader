shader_type canvas_item;

uniform float progress : hint_range(0.0, 1.0);
uniform vec2 numTiles = vec2(16,9);

void fragment() {
	// Called for every pixel the material is visible on.
	vec2 positionInSquare = UV * numTiles;
	vec2 frac = fract(positionInSquare);
	if(frac.x + frac.y >= progress * 2.0){
		discard;
	}
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
