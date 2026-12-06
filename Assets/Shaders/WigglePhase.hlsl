#ifndef FUERADELBUCLE_WIGGLE_PHASE_INCLUDED
#define FUERADELBUCLE_WIGGLE_PHASE_INCLUDED

// Globales (no van en UnityPerMaterial, asi el SRP Batcher sigue funcionando).
// Las setea FeedbackEsquivePhase con Shader.SetGlobalFloat.
float _PhaseWiggleAmp;   // cuanto se corre en X, en unidades del mundo
float _PhaseWiggleFreq;  // ondas por unidad de altura (en radianes)
float _PhaseWiggleSpeed; // que tan rapido viaja la onda

float3 AplicarWigglePhase(float3 positionOS)
{
    if (_PhaseWiggleAmp == 0) return positionOS;

    float3 posMundo = TransformObjectToWorld(positionOS);
    posMundo.x += sin(posMundo.y * _PhaseWiggleFreq - _Time.y * _PhaseWiggleSpeed) * _PhaseWiggleAmp;
    return TransformWorldToObject(posMundo);
}

#endif
