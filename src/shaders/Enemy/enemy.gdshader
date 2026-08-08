shader_type canvas_item;

uniform float progress: hint_range(0.0,1.0);
uniform vec2 numTiles = vec2(16,9);

void vertex() {
	// Called for every vertex the material is visible on.
}

void fragment() {
	// Called for every pixel the material is visible on.
	
	// Trying to achieve some type of modulation to remove the cuttoff
	// of sprite bounds
	vec2 positionInSquare = UV * numTiles;
	vec2 frac = fract(positionInSquare);

	if(COLOR.a > 0.0){
		if((abs(0.5 - UV.x) > .2)){
			//COLOR.a = (0.5 - abs(0.5 - UV.x)) * 2.0;
			if(frac.x + frac.y >= progress * 2.0){
				discard;
			}
		}
	}
	
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
