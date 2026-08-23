#version 330

in vec2 fragTexCoord;
in vec4 fragColor;

out vec4 finalColor;

uniform sampler2D texture0;

uniform vec2 renderSize;   // Resolution of the target texture
uniform float outlineSize; // Outline thickness in pixels
uniform vec4 outlineColor;

void main() {
    vec2 texelSize = 1.0 / renderSize;
    vec4 coreColor = texture(texture0, fragTexCoord);

    // If we are deep inside solid text, keep core color and exit early
    if (coreColor.a >= 0.99) {
        finalColor = coreColor;
        return;
    }

    float maxAlpha = 0.0;
    int rad = int(ceil(outlineSize));

    // Sample neighboring pixels in a circular radius
    for (int x = -rad; x <= rad; x++) {
        for (int y = -rad; y <= rad; y++) {
            // Circle distance check (prevents square outlines)
            float dist = length(vec2(float(x), float(y)));
            if (dist > outlineSize) continue;

            vec2 offset = vec2(float(x), float(y)) * texelSize;
            float sampleAlpha = texture(texture0, fragTexCoord + offset).a;

            // Distance attenuation creates smooth anti-aliased edges
            float edgeFalloff = clamp(outlineSize - dist + 1.0, 0.0, 1.0);
            maxAlpha = max(maxAlpha, sampleAlpha * edgeFalloff);
        }
    }

    vec4 finalOutline = vec4(outlineColor.rgb, maxAlpha * outlineColor.a);
    finalColor = mix(finalOutline, coreColor, coreColor.a);
}