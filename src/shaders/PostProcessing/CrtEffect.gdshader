shader_type canvas_item;
render_mode unshaded, skip_vertex_transform;
uniform sampler2D screen_texture: hint_screen_texture, filter_linear_mipmap;
uniform float speed : hint_range(0.0, 10, 0.1) = 2.5;
uniform float scale: hint_range(0.0, 2.0, 0.1) = 2.0;
uniform float amplitude: hint_range(0.0, 2.0, 0.1) = .2;
uniform float flicker_amount : hint_range(0.0, .1, 0.01) = 0.01;

const float curvature = 7.0;
const float vignette_multiplier = .5;

void vertex() {
	// Called for every vertex the material is visible on.
}

void fragment() {
	// Called for every pixel the material is visible on.
	
	vec2 centered_uv = SCREEN_UV * 2.0 - 1.0;
	vec2 uv_offset = centered_uv.yx / curvature;
	vec2 warped_uv = centered_uv + centered_uv * uv_offset * uv_offset;
	vec3 cutoff = vec3(step(abs(warped_uv.x),1.0) * step(abs(warped_uv.y),1.0));
	
	// Change 2 end values here for effect strength and brightness
	vec3 scanlines = vec3(sin(2.0 * warped_uv.y * 90.0)* 0.2 + .9);
	vec3 vignette = vec3(length(pow(abs(centered_uv), vec2(4.0)) / 3.0));
	
	vec3 screen_color = textureLod(screen_texture, (warped_uv + 1.0) /2.0 , 0.1).rgb
	 * cutoff;// * scanlines;
	screen_color -= vignette * vignette_multiplier;
	
	float wave = sin(FRAGCOORD.y * scale + TIME * speed) * amplitude;
	float flicker = sin(TIME*50.0) * flicker_amount;
	
	//COLOR = vec4(warped_uv, 0.0,1.0);
	COLOR = vec4(screen_color,1.0) + wave + flicker;
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
