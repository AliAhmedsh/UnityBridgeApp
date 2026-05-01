package com.unity3d.player;

import android.app.Activity;
import android.os.Bundle;
import android.widget.TextView;

public class UnityPlayerActivity extends Activity {

    protected UnityPlayer mUnityPlayer;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        TextView textView = new TextView(this);
        textView.setText("Unity Placeholder - Export from Unity to replace this");
        setContentView(textView);
    }

    @Override
    protected void onResume() {
        super.onResume();
    }

    @Override
    protected void onPause() {
        super.onPause();
    }

    @Override
    protected void onDestroy() {
        super.onDestroy();
    }
}
