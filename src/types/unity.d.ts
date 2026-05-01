declare module '@azesmway/react-native-unity' {
  import { Component } from 'react';
  import { ViewStyle } from 'react-native';

  export interface UnityMessageEvent {
    nativeEvent: {
      message: string;
    };
  }

  export interface UnityViewProps {
    style?: ViewStyle;
    onUnityMessage?: (event: UnityMessageEvent) => void;
    onPlayerUnload?: (event: any) => void;
    onPlayerQuit?: (event: any) => void;
  }

  export default class UnityView extends Component<UnityViewProps> {
    sendMessageToUnity(gameObject: string, methodName: string, message: string): void;
    unloadUnity(): void;
    quitUnity(): void;
  }
}
