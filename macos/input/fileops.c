// SPDX-License-Identifier: MPL-2.0
// Temporary installer helper. No recursion, no globbing, no shell execution.
#define _POSIX_C_SOURCE 200112L
#include <errno.h>
#include <stdio.h>
#include <string.h>
#include <sys/stat.h>
#include <unistd.h>
#ifdef SL_LOCAL_TEST
#define BASE "fixture-id5"
#else
#define BASE "/var/opt/hmi/data/ID5"
#endif
#define TX BASE "/SupraLive-"
#define USB BASE "/SupraLive-USB"
#define PLUGINS BASE "/Plugins"
#define LOCK BASE "/GaugeDeck-install-lock"
#define EQ(a,b) (strcmp((a),(b))==0)

static int regular_name(const char *s) {
    size_t n=strlen(s);
    return n && n<=96 && s[0]!='.' && s[0]!='-' && s[n-1]!='.' &&
        !strstr(s,"..") && n==strspn(s,"abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_.-");
}
static const char *suffix(const char *dir) {
    if(strncmp(dir,TX,sizeof(TX)-1)) return NULL;
    const char *id=dir+sizeof(TX)-1;
    if(strspn(id,"0123456789abcdef")!=16) return NULL;
    return id+16;
}
static int directory(const char *dir) {
    struct stat st;
    return !lstat(dir,&st) && S_ISDIR(st.st_mode);
}
static int valid(const char *dir,const char *name) {
    if(EQ(dir,USB)) return EQ(name,"backup");
    if(EQ(dir,USB "/previous")) return EQ(name,"ID6FullSupraLive.manifest")||
        EQ(name,"ID6FullSupraLive.xml")||EQ(name,"libID6FullSupraLive.so")||EQ(name,"supra-live-screen");
    const char *tail=suffix(dir);
    if(!tail) return 0;
    if(!*tail) return EQ(name,"fileops");
    return (EQ(tail,"/new")||EQ(tail,"/previous")||EQ(tail,"/failed")) && regular_name(name);
}
static int clean(const char *dir,int count,char **names) {
    struct stat st;
    char path[512],parent[512];
    if(!directory(BASE)||!directory(dir)||strlen(dir)>=sizeof(parent))return 30;
    if(count==0 && !EQ(dir,PLUGINS) && !EQ(dir,USB))return 31;
    strcpy(parent,dir);
    char *slash=strrchr(parent,'/');
    if(!slash)return 32;
    *slash=0;
    if(!directory(parent))return 33;
    // The caller also checks the full inventory. Check every requested name
    // before deleting the first one. Missing files are OK for partial staging.
    for(int pass=0;pass<2;pass++){
        for(int i=0;i<count;i++){
            if(!valid(dir,names[i]))return 34;
            int n=snprintf(path,sizeof(path),"%s/%s",dir,names[i]);
            if(n<0||(size_t)n>=sizeof(path))return 35;
            if(lstat(path,&st)){
                if(errno==ENOENT)continue;
                return 36;
            }
            if(!S_ISREG(st.st_mode))return 37;
            if(pass && unlink(path))return 38;
        }
    }
    return rmdir(dir)?39:0;
}
int main(int argc,char **argv) {
    struct stat st;
    if(argc==2 && EQ(argv[1],"check"))return 0;
    if(argc==2 && EQ(argv[1],"token")){
        if(lstat(PLUGINS,&st)||!S_ISDIR(st.st_mode))return 40;
        printf("%llu\n",(unsigned long long)st.st_ino);
        return 0;
    }
    if(argc>=3 && EQ(argv[1],"clean"))return clean(argv[2],argc-3,argv+3);
    if(argc==3 && EQ(argv[1],"unlock") && EQ(argv[2],LOCK))return rmdir(LOCK)?41:0;
    if(argc==4 && EQ(argv[1],"move")){
        const char *from=suffix(argv[2]),*to=suffix(argv[3]);
        const char *app=from?argv[3]:argv[2];
        if(strncmp(app,PLUGINS "/",sizeof(PLUGINS))||!regular_name(app+sizeof(PLUGINS)))return 42;
        if(!((from&&(EQ(from,"/new")||EQ(from,"/previous")))||
             (to&&(EQ(to,"/previous")||EQ(to,"/failed")))))return 43;
        if(!directory(argv[2])||!lstat(argv[3],&st)||errno!=ENOENT)return 44;
        return rename(argv[2],argv[3])?45:0;
    }
    return 2;
}
