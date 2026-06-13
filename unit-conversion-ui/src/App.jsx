import { useState, useEffect, useCallback } from 'react'
import { motion, AnimatePresence } from 'framer-motion'
import { getCategories, convert } from './api'
import {
  FaRulerCombined, FaThermometerHalf, FaWeight, FaVectorSquare,
  FaFlask, FaTachometerAlt, FaDatabase, FaExchangeAlt, FaSync
} from 'react-icons/fa'
import './App.css'

// Harsh: icon + color per category — makes the UI feel alive instead of generic.
// The colors shift the background orbs too, so the whole page reacts to your selection.
const CATEGORY_ICONS = {
  length:      FaRulerCombined,
  weight:      FaWeight,
  temperature: FaThermometerHalf,
  area:        FaVectorSquare,
  volume:      FaFlask,
  speed:       FaTachometerAlt,
  data:        FaDatabase,
}

const CATEGORY_COLORS = {
  length:      { from: '#6366f1', to: '#8b5cf6' },
  weight:      { from: '#f59e0b', to: '#ef4444' },
  temperature: { from: '#ef4444', to: '#f97316' },
  area:        { from: '#10b981', to: '#06b6d4' },
  volume:      { from: '#3b82f6', to: '#6366f1' },
  speed:       { from: '#f97316', to: '#eab308' },
  data:        { from: '#8b5cf6', to: '#ec4899' },
}

export default function App() {
  const [categories, setCategories]         = useState([])
  const [selectedCategory, setSelectedCategory] = useState(null)
  const [fromUnit, setFromUnit]             = useState('')
  const [toUnit, setToUnit]                 = useState('')
  const [inputValue, setInputValue]         = useState('')
  const [result, setResult]                 = useState(null)
  const [error, setError]                   = useState(null)
  const [loading, setLoading]               = useState(false)

  // Harsh: load categories once on mount, default to first category + first two units
  useEffect(() => {
    getCategories().then(({ data }) => {
      setCategories(data)
      setSelectedCategory(data[0])
      setFromUnit(data[0].units[0].key)
      setToUnit(data[0].units[1].key)
    })
  }, [])

  const handleCategorySelect = (cat) => {
    setSelectedCategory(cat)
    setFromUnit(cat.units[0].key)
    setToUnit(cat.units[1].key)
    setResult(null)
    setError(null)
    setInputValue('')
  }

  // Harsh: swap just flips from/to — the useEffect below re-triggers the conversion
  const handleSwap = () => {
    setFromUnit(toUnit)
    setToUnit(fromUnit)
    setResult(null)
  }

  const handleConvert = useCallback(async () => {
    if (!inputValue || !selectedCategory) return
    setLoading(true)
    setError(null)
    try {
      const { data } = await convert({
        category: selectedCategory.key,
        fromUnit,
        toUnit,
        value: parseFloat(inputValue),
      })
      setResult(data)
    } catch (err) {
      setError(err.response?.data?.error || 'Something went wrong — check the API is running')
    } finally {
      setLoading(false)
    }
  }, [inputValue, selectedCategory, fromUnit, toUnit])

  // Harsh: re-convert automatically when units change (feels more responsive than making the user click again)
  useEffect(() => {
    if (inputValue) handleConvert()
  }, [fromUnit, toUnit])

  const color = selectedCategory
    ? CATEGORY_COLORS[selectedCategory.key] || { from: '#6366f1', to: '#8b5cf6' }
    : { from: '#6366f1', to: '#8b5cf6' }

  const units = selectedCategory?.units || []

  return (
    <div className="app">
      {/* Harsh: background orbs — purely aesthetic, transitions on category change */}
      <div className="bg-orbs">
        <div className="orb orb1" style={{ background: color.from }} />
        <div className="orb orb2" style={{ background: color.to }} />
      </div>

      <header className="header">
        <motion.div
          initial={{ y: -30, opacity: 0 }}
          animate={{ y: 0, opacity: 1 }}
          className="logo"
        >
          <FaExchangeAlt className="logo-icon" />
          <span>UnitFlow</span>
        </motion.div>
      </header>

      <main className="main">
        {/* Category pills */}
        <motion.div
          className="categories"
          initial={{ opacity: 0, y: 20 }}
          animate={{ opacity: 1, y: 0 }}
        >
          {categories.map((cat) => {
            const Icon   = CATEGORY_ICONS[cat.key] || FaRulerCombined
            const active = selectedCategory?.key === cat.key
            const c      = CATEGORY_COLORS[cat.key] || { from: '#6366f1', to: '#8b5cf6' }
            return (
              <motion.button
                key={cat.key}
                className={`cat-btn ${active ? 'active' : ''}`}
                style={active ? { background: `linear-gradient(135deg, ${c.from}, ${c.to})` } : {}}
                whileHover={{ scale: 1.05 }}
                whileTap={{ scale: 0.97 }}
                onClick={() => handleCategorySelect(cat)}
              >
                <Icon className="cat-icon" />
                <span>{cat.name}</span>
              </motion.button>
            )
          })}
        </motion.div>

        {/* Converter card — re-mounts on category change for the entry animation */}
        <AnimatePresence mode="wait">
          {selectedCategory && (
            <motion.div
              key={selectedCategory.key}
              className="card"
              initial={{ opacity: 0, y: 30 }}
              animate={{ opacity: 1, y: 0 }}
              exit={{ opacity: 0, y: -20 }}
              transition={{ duration: 0.3 }}
            >
              <div
                className="card-header"
                style={{ background: `linear-gradient(135deg, ${color.from}, ${color.to})` }}
              >
                {(() => {
                  const Icon = CATEGORY_ICONS[selectedCategory.key] || FaRulerCombined
                  return <Icon className="card-icon" />
                })()}
                <h2>{selectedCategory.name}</h2>
              </div>

              <div className="converter">
                {/* From */}
                <div className="input-group">
                  <label>From</label>
                  <select
                    value={fromUnit}
                    onChange={e => { setFromUnit(e.target.value); setResult(null) }}
                  >
                    {units.map(u => (
                      <option key={u.key} value={u.key}>{u.name} ({u.symbol})</option>
                    ))}
                  </select>
                  <input
                    type="number"
                    placeholder="Enter value"
                    value={inputValue}
                    onChange={e => setInputValue(e.target.value)}
                    onKeyDown={e => e.key === 'Enter' && handleConvert()}
                  />
                </div>

                {/* Swap — rotates on hover via framer */}
                <motion.button
                  className="swap-btn"
                  whileHover={{ rotate: 180 }}
                  transition={{ duration: 0.3 }}
                  onClick={handleSwap}
                >
                  <FaExchangeAlt />
                </motion.button>

                {/* To */}
                <div className="input-group">
                  <label>To</label>
                  <select
                    value={toUnit}
                    onChange={e => { setToUnit(e.target.value); setResult(null) }}
                  >
                    {units.map(u => (
                      <option key={u.key} value={u.key}>{u.name} ({u.symbol})</option>
                    ))}
                  </select>
                  <div className="result-display">
                    {loading
                      ? <FaSync className="spin" />
                      : result
                        ? <span className="result-value">
                            {result.outputValue.toLocaleString(undefined, { maximumFractionDigits: 8 })}
                          </span>
                        : <span className="placeholder">Result</span>
                    }
                  </div>
                </div>
              </div>

              <button
                className="convert-btn"
                style={{ background: `linear-gradient(135deg, ${color.from}, ${color.to})` }}
                onClick={handleConvert}
                disabled={!inputValue || loading}
              >
                {loading ? 'Converting...' : 'Convert'}
              </button>

              {/* Formula + error — animate in/out */}
              <AnimatePresence>
                {result && (
                  <motion.div
                    className="formula-box"
                    initial={{ opacity: 0, height: 0 }}
                    animate={{ opacity: 1, height: 'auto' }}
                    exit={{ opacity: 0, height: 0 }}
                  >
                    <span className="formula-label">Formula</span>
                    <p className="formula-text">{result.formula}</p>
                  </motion.div>
                )}
                {error && (
                  <motion.div
                    className="error-box"
                    initial={{ opacity: 0 }}
                    animate={{ opacity: 1 }}
                    exit={{ opacity: 0 }}
                  >
                    {error}
                  </motion.div>
                )}
              </AnimatePresence>
            </motion.div>
          )}
        </AnimatePresence>
      </main>

      <footer className="footer">Made with ❤️ by Harsh</footer>
    </div>
  )
}
