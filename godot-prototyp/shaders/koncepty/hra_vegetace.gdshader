shader_type spatial;
render_mode unshaded, cull_back, specular_disabled, shadows_disabled;

void fragment() {
	ALBEDO = COLOR.rgb;
}
