#version 330 core

// Per-vertex attributes from VBO: position (0) and color (1)
layout (location = 0) in vec3 aPosition;
layout (location = 1) in vec4 aColor;

// Transformation matrices: local -> world -> camera -> clip space
uniform mat4 uModel;
uniform mat4 uView;
uniform mat4 uProjection;

// Tint color for day/night dimming and alpha fade
uniform vec4 uColorTint;

out vec4 vColor;

void main()
{
    gl_Position = uProjection * uView * uModel * vec4(aPosition, 1.0);
    vColor = aColor * uColorTint;
}
