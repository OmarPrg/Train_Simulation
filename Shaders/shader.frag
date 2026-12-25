#version 330 core

in vec4 vColor;
out vec4 FragColor;

void main()
{
    // Output the interpolated vertex color directly
    FragColor = vColor;
}
