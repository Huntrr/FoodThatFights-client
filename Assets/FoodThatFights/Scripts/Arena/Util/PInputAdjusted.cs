using System;
using UnityEngine;

public class PInputAdjusted : PInput {
    public readonly PInput real;

    public PInputAdjusted(PInput real) {
        this.real = real;
    }

    public override bool GetTouch(TouchPosition tp) {
        return real.GetTouch(tp);
    }

    public override float GetAcceleration(PhoneAxis a) {
        return real.GetAcceleration(a);
    }

    public override float GetMagnitude() {
		return real.GetMagnitude();
	}

    public override float GetRotation(PhoneAxis a) {
		float unmodifiedRotation = real.GetRotation(a);

        if(a == PhoneAxis.Z) {
            return unmodifiedRotation;
        } else {
            float clampedRotation = Mathf.Clamp(unmodifiedRotation, -PInput.MAX_ROTATION, PInput.MAX_ROTATION);

            if(Mathf.Abs(clampedRotation) < PInput.MIN_ROTATION) {
                return 0f;
            }

            clampedRotation = (Mathf.Abs(clampedRotation) - PInput.MIN_ROTATION) * Mathf.Sign(clampedRotation);

            float degree = clampedRotation / (PInput.MAX_ROTATION - PInput.MIN_ROTATION);

            // output function
            return LINEARITY * degree + ((1 - LINEARITY) * Mathf.Pow(degree, 3f));
        }
	}
}