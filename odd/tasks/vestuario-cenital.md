# Cenital — El vestuario
Branch: codex/vestuario-cenital from e01fd0e. Strategy: ask-on-risk, local only. Estimate: 700 authored lines, excluding Unity serialization.
Checks: Unity 6000.6.2f1 batch Play Mode in a disposable copy, C# compilation, serialized links, git diff --check.

## Specs
S1. “Perfecto, vamos a centrarnos en el nivel cenital, quiero que termines de conectar el movimiento del personaje con las teclas, las animaciones ya estan hechas”. CAD-RF-47: “Movimiento libre en X e Y sin gravedad; animación en 8 direcciones; límites del vestuario; cámara en X e Y”.
S2. “En base a estas especificaciones monta el nivel cenital. si tienes cualquier duda consultame”. Especificacion_detallada_02_Cadiz_CHIRIGOTA.docx §4.10 figure 7, §5.7. “El vestuario”, “38,4 × 21,6 m”, “sin gravedad ni parallax”. Check furniture collisions and data-driven map.
S3. CAD-RF-48/49: “Fila en serpiente en planta: cada miembro sigue al anterior con un ligero retraso (DistanceJoint2D en el plano)”; “Los que esperan no hacen ruido y se reenganchan al tocarlos”. Confirmed: “cada pulsación de E dentro del pasillo deje esperando al último compañero y que se reincorpore automáticamente al tocarlo”.
S4. CAD-RF-50/51: “Municipal de patrulla: ruta por puntos en XY; cono de 7 m; los percheros cortan el raycast; cuatro estados (ronda, sospecha, pitido, persigue)”; “Con dos miembros se pasa a su lado; con cinco, se alerta”. Check return to door on capture.
S5. CAD-RF-52/53: “Recoger los papeles del cuplé por el vestuario; el último en el rincón más alejado; al tenerlos todos, logro”; “Cuplé completo”. Check ordering, persistence and finish. Scope: Cenital only, not lateral progression or rebuilding Menu.

## Tasks
T1 [S1,S2] inline, implemented: scene and movement prerequisite. RED missing body/shared axis, old macetas objective.
T2 [S3,S4,S5] inline, active: playable stealth loop depends on T1 collision layout and actor model.

## Log
L1 En base a estas especificaciones monta el nivel cenital. si tienes cualquier duda consultame
L2 2026-12-16 “Perfecto, adelante” approves single E drop and contact pickup. Balance and temporary art are adjustable. No independent parallel writers: physics layout drives the train, detection and collection in one scene.
L3 Prior movement diff compiled, isolated Play Mode probe inconclusive. Old scene and JSON still referenced macetas and gato. Engram mirror pending (unknown_project).
L4 T1: Tests/CheckCenital.ps1, Unity response-file compilation (57856 bytes), GUID and local scene checks passed. Shared lateral scripts unchanged. Play Mode due with connected loop; not yet verified. Risk: none.
