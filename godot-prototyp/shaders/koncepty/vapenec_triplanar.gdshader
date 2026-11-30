shader_type spatial;
render_mode specular_disabled, cull_back;
// Koncept voxel-kameny: world-space triplanár + vertex COLOR
// (světlejší horní hrany, tmavší spodky ze sítě kamene).
uniform sampler2D albedo : source_color, filter_linear_mipmap, repeat_enable;
uniform sampler2D albedo_vrch : source_color, filter_linear_mipmap, repeat_enable;
uniform float metry_na_opakovani = 1.2;
uniform vec3 uv_offset = vec3(0.0);
uniform float ostrost = 6.0;
uniform float ramp_soft = 0.12;
uniform float shadow_level = 0.32;
uniform float light_gain = 0.80;
uniform float albedo_nasobek = 1.0;
varying vec3 wpos;
varying vec3 wnrm;
varying vec3 vcol;

void vertex() {
	wpos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	wnrm = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	vcol = COLOR.rgb;
}

void fragment() {
	vec3 n = normalize(wnrm);
	float s = max(metry_na_opakovani, 1e-5);
	vec3 q = (wpos + uv_offset) / s;
	vec3 w = pow(abs(n), vec3(ostrost));
	w /= max(w.x + w.y + w.z, 1e-5);
	vec3 ty = texture(albedo_vrch, q.xz).rgb;
	vec3 tx = texture(albedo, q.zy).rgb * w.x
		+ ty * w.y
		+ texture(albedo, q.xy).rgb * w.z;
	// trochu ztmavit vodorovné „spáry“ vrstvení už je v textuře;
	// vertex barva zesvětlí sražené hrany a ztmaví spodky
	ALBEDO = clamp(tx * vcol * albedo_nasobek, vec3(0.0), vec3(1.0));
	ROUGHNESS = 0.88;
}

void light() {
	float ndl = dot(NORMAL, LIGHT);
	float t = smoothstep(0.0, ramp_soft, ndl);
	float lit = mix(shadow_level * mix(0.50, 1.0, smoothstep(-1.0, 0.0, ndl)), 1.0, t * ATTENUATION);
	DIFFUSE_LIGHT += LIGHT_COLOR * lit * light_gain;
}
