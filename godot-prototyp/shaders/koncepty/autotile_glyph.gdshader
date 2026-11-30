shader_type spatial;
render_mode unshaded, cull_back, depth_draw_opaque;
// Koncept voxel-autotile: vrstva Texture2DArray z UV2.x, odstín směru z COLOR.
uniform sampler2DArray glyphs : source_color, filter_nearest, repeat_disable;
varying vec2 uv;
varying float vrstva;
varying vec3 odstin;

void vertex() {
	uv = UV;
	vrstva = UV2.x;
	odstin = COLOR.rgb;
}

void fragment() {
	vec4 t = texture(glyphs, vec3(uv, vrstva));
	if (t.a < 0.12) discard;
	ALBEDO = t.rgb * odstin;
	ALPHA = t.a;
}
