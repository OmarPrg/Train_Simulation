#version 330 core

in vec4 vColor;
out vec4 FragColor;

void main()
{
    // بياخد اللون المتدرج زي ما هو ويطلعه على الشاشة
    FragColor = vColor;
}
