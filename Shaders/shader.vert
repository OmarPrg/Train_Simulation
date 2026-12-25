#version 330 core

// كل نقطة جاية من الـ VBO فيها مكان (0) ولون (1)
layout (location = 0) in vec3 aPosition;
layout (location = 1) in vec4 aColor;

// مصفوفات التحويل: مكان الشكل -> مكان الكاميرا -> الشاشة
uniform mat4 uModel;
uniform mat4 uView;
uniform mat4 uProjection;

// لون بنضربه في لون النقط عشان نغمق بالليل أو نغير الشفافية
uniform vec4 uColorTint;

out vec4 vColor;

void main()
{
    gl_Position = uProjection * uView * uModel * vec4(aPosition, 1.0);
    vColor = aColor * uColorTint;
}
