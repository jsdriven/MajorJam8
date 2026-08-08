shader_type canvas_item;

uniform float poison_strength: hint_range(0.6,1.0) = 1.0;
uniform float slow_strength: hint_range(0.6,1.0) = 1.0;


void vertex() {
	// Called for every vertex the material is visible on.
}

void fragment() {
	// Called for every pixel the material is visible on.
	if(poison_strength < 1.0){
		COLOR.r = COLOR.r - (1.0 - poison_strength);
		COLOR.b = COLOR.b - (1.0 - poison_strength);
	}
	if(slow_strength < 1.0){
		COLOR.r = COLOR.r - (1.0 - slow_strength);
		COLOR.g = COLOR.g - (1.0 - slow_strength);
	}
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
