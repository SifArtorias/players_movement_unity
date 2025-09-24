import win32pipe, win32file, pywintypes
import struct

pipe_name = r'\\.\pipe\UnityMediaPipeBody'

while True:
    try:
        # connect to the server
        handle = win32file.CreateFile(
            pipe_name,
            win32file.GENERIC_WRITE,
            0, None,
            win32file.OPEN_EXISTING,
            0, None
        )
        break
    except pywintypes.error:
        print("Waiting for Unity to start...")
        
# Send a message
msg = "Hello Unity!"
data = msg.encode('utf-8')
length = struct.pack('I', len(data))
win32file.WriteFile(handle, length + data)
win32file.CloseHandle(handle)