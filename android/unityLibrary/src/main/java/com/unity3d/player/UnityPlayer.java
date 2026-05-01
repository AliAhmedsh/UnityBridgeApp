package com.unity3d.player;

import android.app.Activity;
import android.view.Surface;
import android.view.SurfaceHolder;
import android.view.SurfaceView;

public class UnityPlayer extends SurfaceView implements SurfaceHolder.Callback {

    public UnityPlayer(Activity activity) {
        super(activity);
        getHolder().addCallback(this);
    }

    @Override
    public void surfaceCreated(SurfaceHolder holder) {
    }

    @Override
    public void surfaceChanged(SurfaceHolder holder, int format, int width, int height) {
    }

    @Override
    public void surfaceDestroyed(SurfaceHolder holder) {
    }

    public void windowFocusChanged(boolean hasFocus) {
    }

    public void onResume() {
    }

    public void onPause() {
    }

    public void onDestroy() {
    }

    public static void unload() {
    }

    public void quit() {
    }
}
