#version 330 core

// Vertex attributes from VBO: position (location 0) + RGBA color (location 1)
layout (location = 0) in vec3 aPosition;
layout (location = 1) in vec4 aColor;

// Matrices for transforming local shape coordinates -> world -> camera -> screen
uniform mat4 uModel;
uniform mat4 uView;
uniform mat4 uProjection;

// Optional color tint multiplier (default vec4(1.0) = no change)
uniform vec4 uColorTint;

out vec4 vColor;

void main()
{
    gl_Position = uProjection * uView * uModel * vec4(aPosition, 1.0);
    vColor = aColor * uColorTint;
}
