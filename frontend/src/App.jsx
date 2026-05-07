import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import StoryList from './components/StoryList';
import StoryDetail from './components/StoryDetail';
import './App.css';

function App() {
  return (
    <Router>
      <Routes>
        <Route path="/" element={<StoryList />} />
        <Route path="/story/:id" element={<StoryDetail />} />
      </Routes>
    </Router>
  );
}

export default App;
