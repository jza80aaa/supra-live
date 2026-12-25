# SPDX-License-Identifier: MPL-2.0
"""Loopback-only, in-memory SSH fixture. No shell, no real commands."""
import base64, hashlib, socket, subprocess, sys, threading
from pathlib import Path
import paramiko as p

class Local(p.ServerInterface):
    def check_auth_password(self, user, password):
        if (user, password)==('fixture', 'test-only'):
            return p.AUTH_SUCCESSFUL
        return p.AUTH_FAILED
    def get_allowed_auths(self, user):
        return 'password'
    def check_channel_request(self, kind, chanid):
        return p.OPEN_SUCCEEDED if kind=='session' else p.OPEN_FAILED_ADMINISTRATIVELY_PROHIBITED
    def check_channel_exec_request(self, channel, command):
        if command not in (b'identify', b'echo-bytes'):
            return False
        self.command=command
        return True

key=p.RSAKey.generate(2048)
fp="SHA256:"+base64.b64encode(hashlib.sha256(key.asbytes()).digest()).decode().rstrip('=')
with socket.socket() as listener:
    listener.bind(('127.0.0.1',0))
    listener.settimeout(25)
    listener.listen(1)
    cmd=['dotnet',str(Path(__file__).parent/'bin/Release/net10.0/Sim.dll'),'--transport',
         sys.argv[1],str(listener.getsockname()[1]),fp]
    with subprocess.Popen(cmd) as client:
        timer=threading.Timer(55,client.kill)
        timer.start()
        try:
            sock,_=listener.accept()
            with p.Transport(sock) as conn:
                conn.add_server_key(key)
                server=Local()
                conn.start_server(server=server)
                for expected in (b'identify',b'echo-bytes'):
                    channel=conn.accept(20)
                    channel.settimeout(20)
                    data=channel.makefile('rb').read()
                    assert server.command==expected
                    channel.sendall(data if data else b'fixture')
                    channel.send_exit_status(0)
                    channel.shutdown_write()
                    channel.close()
                if client.wait(timeout=15)!=0:
                    raise RuntimeError("SSH transport test failed")
        finally:
            timer.cancel()
            if client.poll() is None:
                client.kill()
