import React, { useRef, useState } from 'react';
import {
  View,
  Text,
  TouchableOpacity,
  StyleSheet,
  SafeAreaView,
} from 'react-native';
// import UnityView from '@azesmway/react-native-unity';

export default function UnityScreen() {
  const unityRef = useRef<any>(null);
  const [message, setMessage] = useState('Waiting for Unity...');

  const sendColorToUnity = (color: string) => {
    // unityRef.current?.sendMessageToUnity(
    //   'Cube',          // GameObject name in Unity scene
    //   'ChangeColor',   // Method name in NativeBridge.cs
    //   color            // Argument passed to the method
    // );
    setMessage(`Sent color: ${color} (Unity not connected - export Unity project first)`);
  };

  // const onUnityMessage = (result: any) => {
  //   const data = result.nativeEvent?.message;
  //   setMessage(data || 'Message received');
  // };

  return (
    <SafeAreaView style={styles.container}>
      <Text style={styles.title}>Unity + React Native Bridge</Text>
      <View style={styles.unity}>
        <Text style={{color: '#fff', textAlign: 'center', padding: 20}}>
          Unity View Placeholder{'\n'}
          Export Unity project to enable
        </Text>
      </View>
      <Text style={styles.message}>{message}</Text>
      <View style={styles.buttons}>
        {['red', 'blue', 'green'].map((color) => (
          <TouchableOpacity
            key={color}
            style={[styles.btn, { backgroundColor: color }]}
            onPress={() => sendColorToUnity(color)}
          >
            <Text style={styles.btnText}>{color.toUpperCase()}</Text>
          </TouchableOpacity>
        ))}
      </View>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#111' },
  title: { color: '#fff', fontSize: 16, fontWeight: '500', textAlign: 'center', padding: 12 },
  unity: { width: '100%', height: 300 },
  message: { color: '#aaa', fontSize: 13, textAlign: 'center', marginTop: 12 },
  buttons: { flexDirection: 'row', justifyContent: 'center', gap: 12, marginTop: 20 },
  btn: { paddingHorizontal: 24, paddingVertical: 12, borderRadius: 8 },
  btnText: { color: '#fff', fontWeight: '500', fontSize: 14 },
});
