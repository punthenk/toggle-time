
shader_type canvas_item;

uniform vec4 background_color : source_color = vec4(0.96, 0.96, 0.95, 1.0);
uniform vec4 glow_color : source_color = vec4(1.0, 0.15, 0.20, 1.0);

uniform float glow_strength : hint_range(0.0, 1.0) = 0.20;
uniform float glow_size : hint_range(0.1, 1.0) = 0.65;
uniform float vignette_strength : hint_range(0.0, 1.0) = 0.12;

void fragment() {
	vec2 uv = UV;

	// Base background
	vec3 color = background_color.rgb;

	// Corner glow
	float glow = 0.0;

	glow += 1.0 - smoothstep(0.0, glow_size, distance(uv, vec2(0.0, 0.0)));
	glow += 1.0 - smoothstep(0.0, glow_size, distance(uv, vec2(1.0, 0.0)));
	glow += 1.0 - smoothstep(0.0, glow_size, distance(uv, vec2(0.0, 1.0)));
	glow += 1.0 - smoothstep(0.0, glow_size, distance(uv, vec2(1.0, 1.0)));

	glow = clamp(glow, 0.0, 1.0);

	color = mix(color, glow_color.rgb, glow * glow_strength);

	// Subtle vignette
	float edge = distance(uv, vec2(0.5));
	float vignette = smoothstep(0.35, 0.8, edge);

	color *= 1.0 - vignette * vignette_strength;

	COLOR = vec4(color, 1.0);
}
