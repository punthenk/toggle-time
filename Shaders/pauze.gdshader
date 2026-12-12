
shader_type canvas_item;

uniform sampler2D screen_texture : hint_screen_texture,
	filter_linear_mipmap;

uniform float scanline_strength : hint_range(0.0, 1.0) = 0.18;
uniform float noise_strength : hint_range(0.0, 0.2) = 0.035;
uniform float distortion : hint_range(0.0, 0.02) = 0.003;
uniform float darken : hint_range(0.0, 1.0) = 0.18;
uniform float flicker_strength : hint_range(0.0, 0.1) = 0.015;

float random(vec2 uv) {
	return fract(sin(dot(uv, vec2(12.9898, 78.233)))
			* 43758.5453);
}

void fragment() {
	vec2 uv = SCREEN_UV;

	// Slight horizontal distortion
	float wobble = sin(uv.y * 45.0 + TIME * 3.0)
			* distortion * 0.4;

	uv.x += wobble;

	// Sample screen
	vec3 color = texture(screen_texture, uv).rgb;

	// CRT scanlines
	float line = mod(
		floor(SCREEN_UV.y / SCREEN_PIXEL_SIZE.y),
		2.0
	);

	color *= 1.0 - line * scanline_strength;

	// Animated static noise
	float noise = random(
		floor(SCREEN_UV * vec2(800.0, 450.0))
				+ vec2(TIME * 30.0)
	);

	color += (noise - 0.5) * noise_strength;

	// Moving VHS tracking line
	float tracking = fract(TIME * 0.18);

	float tracking_line = 1.0 - smoothstep(
		0.0,
		0.025,
		abs(SCREEN_UV.y - tracking)
	);

	color += tracking_line * 0.08;

	// Subtle flicker
	float flicker = 1.0
			- sin(TIME * 18.0) * flicker_strength;

	color *= flicker;

	// Darken image
	color *= 1.0 - darken;

	COLOR = vec4(color, 1.0);
}
