shader_type spatial;
render_mode specular_disabled, cull_back;
// Koncept voxel-textura: typová textura buď z UV stěny (per-voxel), nebo triplanár ze světové polohy.
// Vzorec vah jako skala-studie/rock.gdshader (pow(abs(n), ostrost)). Na osově zarovnaných kostkách
// je váha jedné osy 1 — mix se projeví až na šikmé ploše.
uniform sampler2D albedo : source_color, filter_linear_mipmap, repeat_enable;
uniform int rezim = 1;                 // 0 = per-voxel (UV z meshe), 1 = triplanár ze světa
uniform float metry_na_opakovani = 2.0;
uniform vec3 uv_offset = vec3(0.0);
uniform float ostrost = 8.0;
uniform float ramp_soft = 0.12;
uniform float shadow_level = 0.40;
uniform float light_gain = 0.85;
varying vec3 wpos;
varying vec3 wnrm;

void vertex() {
	wpos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	wnrm = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
}

void fragment() {
	vec3 n = normalize(wnrm);
	if (rezim == 0) {
		ALBEDO = texture(albedo, UV).rgb;
	} else {
		float s = max(metry_na_opakovani, 1e-5);
		vec3 q = (wpos + uv_offset) / s;
		vec3 w = pow(abs(n), vec3(ostrost));
		w /= max(w.x + w.y + w.z, 1e-5);
		vec3 tx = texture(albedo, q.zy).rgb * w.x
			+ texture(albedo, q.xz).rgb * w.y
			+ texture(albedo, q.xy).rgb * w.z;
		ALBEDO = tx;
	}
	ROUGHNESS = 0.85;
}

void light() {
	float ndl = dot(NORMAL, LIGHT);
	float t = smoothstep(0.0, ramp_soft, ndl);
	float lit = mix(shadow_level * mix(0.55, 1.0, smoothstep(-1.0, 0.0, ndl)), 1.0, t * ATTENUATION);
	DIFFUSE_LIGHT += LIGHT_COLOR * lit * light_gain;
}
