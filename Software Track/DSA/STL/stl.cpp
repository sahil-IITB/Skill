#include<iostream>
#include<utility>
#include<vector>
#include<list>
#include<deque>
#include<stack>
#include<queue>
#include<set>
#include<unordered_set>
#include<map>


using std::cout;
using std::cin;
using std::endl;
using std::string;
using std::pair;
using std::vector;
using std::list;
using std::deque;
using std::stack;
using std::queue;
using std::priority_queue;
using std::set;
using std::multiset;
using std::unordered_set;
using std::map;


void pairs(){
    pair<int, int> p = {1, 2};

    cout << p.first << endl;
    cout << p.second << endl;

    pair<int, pair<int, int>> p2 = {1, {3, 4}};

    cout << p2.first << endl;
    cout << p2.second.first << endl;
    cout << p2.second.second << endl;
}

void vectors(){
    vector<int> v;

    v.push_back(1);
    v.emplace_back(2);

    vector<pair<int,int>> v2;
    v2.push_back({1, 2});
    v2.emplace_back(1,2);

    vector<int> v3(5,100);

    vector<int>::iterator itr = v3.begin();

    itr++;
    cout << *(itr) << endl; 

    for(vector<int>::iterator i = v3.begin(); i != v3.end(); i++){
        cout << *(i) << endl;
    }

    cout << "====================" << endl;

    for(auto i = v3.begin(); i != v3.end(); i++){
        cout << *(i) << endl;
    }

    cout << "====================" << endl;

    for(auto it : v){
        cout << it << endl;
    }

    v3.erase(v3.begin() + 2);

    v3.insert(v3.begin() + 1, 2, 4);

    cout << v.size() << endl;;

    v3.pop_back();
    
    v.swap(v3);

    v.clear();

    cout << v.empty() << endl;
}

void lists(){
    list<int> ls;

    ls.push_back(23);
    ls.emplace_back(34);

    ls.push_front(1);
    ls.emplace_front(2);
}

void deques(){
    deque<int> dq;

    dq.push_back(1);
    dq.emplace_back(2);
    dq.push_front(4);
    dq.emplace_front(10);

    dq.pop_back();
    dq.pop_front();

    cout << dq.back() << endl;
    cout << dq.front() << endl;
}

void stacks(){
    stack<int> st;

    st.push(1);
    st.push(2);
    st.push(3);
    st.push(4);
    st.push(5);
    st.emplace(6);

    cout << st.top() << endl;
    st.pop();
    cout << st.size() << endl;
    cout << st.empty() << endl;

    stack<int> st2;
    st.swap(st2);

}

void queues(){
    queue<int> q;

    q.push(1);
    q.push(2);
    q.push(3);
    q.emplace(4);

    cout << q.back() << endl;
    cout << q.front() << endl;
    q.pop();
}

void priority(){
    priority_queue<int> pq;

    pq.push(1);
    pq.push(2);
    pq.push(3);
    pq.push(4);
    cout << pq.top() << endl;
}

void sets(){
    set<int> s;
    
    s.insert(1);
    s.insert(2);
    s.emplace(3);
    s.insert(3);

    auto loc = s.find(3);
    if(loc != s.end()){
        cout << *loc << endl;
    }

    s.erase(3);

    cout << s.count(3) << endl;

    
}

void multisets(){
    multiset<int> ms;

    ms.insert(1);
    ms.insert(1);
    ms.insert(1);
    ms.insert(1);
    ms.insert(1);

    // ms.erase(1);

    ms.erase(ms.find(1));
}

void unorderedSets(){
    unordered_set<int> us;
}

void maps(){
    map<int, int> m;

    m[1] = 2;
    m[2] = 4;
    m[3] = 6;

    auto it = m.find(1);
    cout << it -> first << endl;
    cout << it -> second << endl;
}

int main() {
    // pairs();
    // vectors();
    // lists();
    // deques();
    // stacks();
    // queues();
    // priority();
    // sets();
    // unorderedSets();
    maps();


    return 0;
}